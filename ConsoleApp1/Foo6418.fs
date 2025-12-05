namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6418 =
    | Foo of Foo6417
    | Bar

[<RequireQualifiedAccess>]
module Foo6418 =
    let foo: Foo6418 = Foo6418.Foo Foo6417.foo

    let tryGetFoo (foo: Foo6418) : Foo6417 option =
        match foo with
        | Foo6418.Foo foo -> Some foo
        | Foo6418.Bar -> None
