namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2418 =
    | Foo of Foo2417
    | Bar

[<RequireQualifiedAccess>]
module Foo2418 =
    let foo: Foo2418 = Foo2418.Foo Foo2417.foo

    let tryGetFoo (foo: Foo2418) : Foo2417 option =
        match foo with
        | Foo2418.Foo foo -> Some foo
        | Foo2418.Bar -> None
