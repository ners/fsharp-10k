namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8478 =
    | Foo of Foo8477
    | Bar

[<RequireQualifiedAccess>]
module Foo8478 =
    let foo: Foo8478 = Foo8478.Foo Foo8477.foo

    let tryGetFoo (foo: Foo8478) : Foo8477 option =
        match foo with
        | Foo8478.Foo foo -> Some foo
        | Foo8478.Bar -> None
