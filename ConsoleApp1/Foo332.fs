namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo332 =
    | Foo of Foo331
    | Bar

[<RequireQualifiedAccess>]
module Foo332 =
    let foo: Foo332 = Foo332.Foo Foo331.foo

    let tryGetFoo (foo: Foo332) : Foo331 option =
        match foo with
        | Foo332.Foo foo -> Some foo
        | Foo332.Bar -> None
