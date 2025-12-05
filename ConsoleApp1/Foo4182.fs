namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4182 =
    | Foo of Foo4181
    | Bar

[<RequireQualifiedAccess>]
module Foo4182 =
    let foo: Foo4182 = Foo4182.Foo Foo4181.foo

    let tryGetFoo (foo: Foo4182) : Foo4181 option =
        match foo with
        | Foo4182.Foo foo -> Some foo
        | Foo4182.Bar -> None
