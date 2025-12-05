namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo588 =
    | Foo of Foo587
    | Bar

[<RequireQualifiedAccess>]
module Foo588 =
    let foo: Foo588 = Foo588.Foo Foo587.foo

    let tryGetFoo (foo: Foo588) : Foo587 option =
        match foo with
        | Foo588.Foo foo -> Some foo
        | Foo588.Bar -> None
