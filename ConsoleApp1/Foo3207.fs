namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3207 =
    | Foo of Foo3206
    | Bar

[<RequireQualifiedAccess>]
module Foo3207 =
    let foo: Foo3207 = Foo3207.Foo Foo3206.foo

    let tryGetFoo (foo: Foo3207) : Foo3206 option =
        match foo with
        | Foo3207.Foo foo -> Some foo
        | Foo3207.Bar -> None
