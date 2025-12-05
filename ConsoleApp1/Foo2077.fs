namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2077 =
    | Foo of Foo2076
    | Bar

[<RequireQualifiedAccess>]
module Foo2077 =
    let foo: Foo2077 = Foo2077.Foo Foo2076.foo

    let tryGetFoo (foo: Foo2077) : Foo2076 option =
        match foo with
        | Foo2077.Foo foo -> Some foo
        | Foo2077.Bar -> None
