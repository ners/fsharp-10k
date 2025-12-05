namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo297 =
    | Foo of Foo296
    | Bar

[<RequireQualifiedAccess>]
module Foo297 =
    let foo: Foo297 = Foo297.Foo Foo296.foo

    let tryGetFoo (foo: Foo297) : Foo296 option =
        match foo with
        | Foo297.Foo foo -> Some foo
        | Foo297.Bar -> None
