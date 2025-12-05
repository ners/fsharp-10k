namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5419 =
    | Foo of Foo5418
    | Bar

[<RequireQualifiedAccess>]
module Foo5419 =
    let foo: Foo5419 = Foo5419.Foo Foo5418.foo

    let tryGetFoo (foo: Foo5419) : Foo5418 option =
        match foo with
        | Foo5419.Foo foo -> Some foo
        | Foo5419.Bar -> None
