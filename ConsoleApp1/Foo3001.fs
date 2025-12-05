namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3001 =
    | Foo of Foo3000
    | Bar

[<RequireQualifiedAccess>]
module Foo3001 =
    let foo: Foo3001 = Foo3001.Foo Foo3000.foo

    let tryGetFoo (foo: Foo3001) : Foo3000 option =
        match foo with
        | Foo3001.Foo foo -> Some foo
        | Foo3001.Bar -> None
