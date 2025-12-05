namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2876 =
    | Foo of Foo2875
    | Bar

[<RequireQualifiedAccess>]
module Foo2876 =
    let foo: Foo2876 = Foo2876.Foo Foo2875.foo

    let tryGetFoo (foo: Foo2876) : Foo2875 option =
        match foo with
        | Foo2876.Foo foo -> Some foo
        | Foo2876.Bar -> None
