namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5683 =
    | Foo of Foo5682
    | Bar

[<RequireQualifiedAccess>]
module Foo5683 =
    let foo: Foo5683 = Foo5683.Foo Foo5682.foo

    let tryGetFoo (foo: Foo5683) : Foo5682 option =
        match foo with
        | Foo5683.Foo foo -> Some foo
        | Foo5683.Bar -> None
