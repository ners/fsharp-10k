namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8817 =
    | Foo of Foo8816
    | Bar

[<RequireQualifiedAccess>]
module Foo8817 =
    let foo: Foo8817 = Foo8817.Foo Foo8816.foo

    let tryGetFoo (foo: Foo8817) : Foo8816 option =
        match foo with
        | Foo8817.Foo foo -> Some foo
        | Foo8817.Bar -> None
