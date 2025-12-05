namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3332 =
    | Foo of Foo3331
    | Bar

[<RequireQualifiedAccess>]
module Foo3332 =
    let foo: Foo3332 = Foo3332.Foo Foo3331.foo

    let tryGetFoo (foo: Foo3332) : Foo3331 option =
        match foo with
        | Foo3332.Foo foo -> Some foo
        | Foo3332.Bar -> None
