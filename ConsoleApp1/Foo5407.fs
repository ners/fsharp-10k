namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5407 =
    | Foo of Foo5406
    | Bar

[<RequireQualifiedAccess>]
module Foo5407 =
    let foo: Foo5407 = Foo5407.Foo Foo5406.foo

    let tryGetFoo (foo: Foo5407) : Foo5406 option =
        match foo with
        | Foo5407.Foo foo -> Some foo
        | Foo5407.Bar -> None
