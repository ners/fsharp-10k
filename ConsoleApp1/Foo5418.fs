namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5418 =
    | Foo of Foo5417
    | Bar

[<RequireQualifiedAccess>]
module Foo5418 =
    let foo: Foo5418 = Foo5418.Foo Foo5417.foo

    let tryGetFoo (foo: Foo5418) : Foo5417 option =
        match foo with
        | Foo5418.Foo foo -> Some foo
        | Foo5418.Bar -> None
