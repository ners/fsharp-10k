namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2131 =
    | Foo of Foo2130
    | Bar

[<RequireQualifiedAccess>]
module Foo2131 =
    let foo: Foo2131 = Foo2131.Foo Foo2130.foo

    let tryGetFoo (foo: Foo2131) : Foo2130 option =
        match foo with
        | Foo2131.Foo foo -> Some foo
        | Foo2131.Bar -> None
