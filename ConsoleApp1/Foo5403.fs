namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5403 =
    | Foo of Foo5402
    | Bar

[<RequireQualifiedAccess>]
module Foo5403 =
    let foo: Foo5403 = Foo5403.Foo Foo5402.foo

    let tryGetFoo (foo: Foo5403) : Foo5402 option =
        match foo with
        | Foo5403.Foo foo -> Some foo
        | Foo5403.Bar -> None
