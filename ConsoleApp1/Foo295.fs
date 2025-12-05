namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo295 =
    | Foo of Foo294
    | Bar

[<RequireQualifiedAccess>]
module Foo295 =
    let foo: Foo295 = Foo295.Foo Foo294.foo

    let tryGetFoo (foo: Foo295) : Foo294 option =
        match foo with
        | Foo295.Foo foo -> Some foo
        | Foo295.Bar -> None
