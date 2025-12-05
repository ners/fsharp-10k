namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3186 =
    | Foo of Foo3185
    | Bar

[<RequireQualifiedAccess>]
module Foo3186 =
    let foo: Foo3186 = Foo3186.Foo Foo3185.foo

    let tryGetFoo (foo: Foo3186) : Foo3185 option =
        match foo with
        | Foo3186.Foo foo -> Some foo
        | Foo3186.Bar -> None
