namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5165 =
    | Foo of Foo5164
    | Bar

[<RequireQualifiedAccess>]
module Foo5165 =
    let foo: Foo5165 = Foo5165.Foo Foo5164.foo

    let tryGetFoo (foo: Foo5165) : Foo5164 option =
        match foo with
        | Foo5165.Foo foo -> Some foo
        | Foo5165.Bar -> None
