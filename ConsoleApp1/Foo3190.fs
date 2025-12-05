namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3190 =
    | Foo of Foo3189
    | Bar

[<RequireQualifiedAccess>]
module Foo3190 =
    let foo: Foo3190 = Foo3190.Foo Foo3189.foo

    let tryGetFoo (foo: Foo3190) : Foo3189 option =
        match foo with
        | Foo3190.Foo foo -> Some foo
        | Foo3190.Bar -> None
