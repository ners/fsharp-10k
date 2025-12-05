namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo278 =
    | Foo of Foo277
    | Bar

[<RequireQualifiedAccess>]
module Foo278 =
    let foo: Foo278 = Foo278.Foo Foo277.foo

    let tryGetFoo (foo: Foo278) : Foo277 option =
        match foo with
        | Foo278.Foo foo -> Some foo
        | Foo278.Bar -> None
