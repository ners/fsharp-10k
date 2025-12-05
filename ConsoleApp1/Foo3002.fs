namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3002 =
    | Foo of Foo3001
    | Bar

[<RequireQualifiedAccess>]
module Foo3002 =
    let foo: Foo3002 = Foo3002.Foo Foo3001.foo

    let tryGetFoo (foo: Foo3002) : Foo3001 option =
        match foo with
        | Foo3002.Foo foo -> Some foo
        | Foo3002.Bar -> None
