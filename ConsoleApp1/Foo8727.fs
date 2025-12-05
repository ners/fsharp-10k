namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8727 =
    | Foo of Foo8726
    | Bar

[<RequireQualifiedAccess>]
module Foo8727 =
    let foo: Foo8727 = Foo8727.Foo Foo8726.foo

    let tryGetFoo (foo: Foo8727) : Foo8726 option =
        match foo with
        | Foo8727.Foo foo -> Some foo
        | Foo8727.Bar -> None
