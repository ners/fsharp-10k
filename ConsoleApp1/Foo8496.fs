namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8496 =
    | Foo of Foo8495
    | Bar

[<RequireQualifiedAccess>]
module Foo8496 =
    let foo: Foo8496 = Foo8496.Foo Foo8495.foo

    let tryGetFoo (foo: Foo8496) : Foo8495 option =
        match foo with
        | Foo8496.Foo foo -> Some foo
        | Foo8496.Bar -> None
