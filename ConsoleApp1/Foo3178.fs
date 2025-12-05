namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3178 =
    | Foo of Foo3177
    | Bar

[<RequireQualifiedAccess>]
module Foo3178 =
    let foo: Foo3178 = Foo3178.Foo Foo3177.foo

    let tryGetFoo (foo: Foo3178) : Foo3177 option =
        match foo with
        | Foo3178.Foo foo -> Some foo
        | Foo3178.Bar -> None
