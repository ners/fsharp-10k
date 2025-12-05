namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo283 =
    | Foo of Foo282
    | Bar

[<RequireQualifiedAccess>]
module Foo283 =
    let foo: Foo283 = Foo283.Foo Foo282.foo

    let tryGetFoo (foo: Foo283) : Foo282 option =
        match foo with
        | Foo283.Foo foo -> Some foo
        | Foo283.Bar -> None
