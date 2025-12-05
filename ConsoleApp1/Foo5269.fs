namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5269 =
    | Foo of Foo5268
    | Bar

[<RequireQualifiedAccess>]
module Foo5269 =
    let foo: Foo5269 = Foo5269.Foo Foo5268.foo

    let tryGetFoo (foo: Foo5269) : Foo5268 option =
        match foo with
        | Foo5269.Foo foo -> Some foo
        | Foo5269.Bar -> None
