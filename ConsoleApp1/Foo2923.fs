namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2923 =
    | Foo of Foo2922
    | Bar

[<RequireQualifiedAccess>]
module Foo2923 =
    let foo: Foo2923 = Foo2923.Foo Foo2922.foo

    let tryGetFoo (foo: Foo2923) : Foo2922 option =
        match foo with
        | Foo2923.Foo foo -> Some foo
        | Foo2923.Bar -> None
