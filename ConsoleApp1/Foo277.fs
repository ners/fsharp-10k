namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo277 =
    | Foo of Foo276
    | Bar

[<RequireQualifiedAccess>]
module Foo277 =
    let foo: Foo277 = Foo277.Foo Foo276.foo

    let tryGetFoo (foo: Foo277) : Foo276 option =
        match foo with
        | Foo277.Foo foo -> Some foo
        | Foo277.Bar -> None
