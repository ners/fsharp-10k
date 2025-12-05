namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo282 =
    | Foo of Foo281
    | Bar

[<RequireQualifiedAccess>]
module Foo282 =
    let foo: Foo282 = Foo282.Foo Foo281.foo

    let tryGetFoo (foo: Foo282) : Foo281 option =
        match foo with
        | Foo282.Foo foo -> Some foo
        | Foo282.Bar -> None
