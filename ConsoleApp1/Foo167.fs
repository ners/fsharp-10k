namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo167 =
    | Foo of Foo166
    | Bar

[<RequireQualifiedAccess>]
module Foo167 =
    let foo: Foo167 = Foo167.Foo Foo166.foo

    let tryGetFoo (foo: Foo167) : Foo166 option =
        match foo with
        | Foo167.Foo foo -> Some foo
        | Foo167.Bar -> None
