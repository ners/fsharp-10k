namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo296 =
    | Foo of Foo295
    | Bar

[<RequireQualifiedAccess>]
module Foo296 =
    let foo: Foo296 = Foo296.Foo Foo295.foo

    let tryGetFoo (foo: Foo296) : Foo295 option =
        match foo with
        | Foo296.Foo foo -> Some foo
        | Foo296.Bar -> None
