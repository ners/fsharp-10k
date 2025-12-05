namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5773 =
    | Foo of Foo5772
    | Bar

[<RequireQualifiedAccess>]
module Foo5773 =
    let foo: Foo5773 = Foo5773.Foo Foo5772.foo

    let tryGetFoo (foo: Foo5773) : Foo5772 option =
        match foo with
        | Foo5773.Foo foo -> Some foo
        | Foo5773.Bar -> None
