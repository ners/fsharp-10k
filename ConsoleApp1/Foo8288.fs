namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8288 =
    | Foo of Foo8287
    | Bar

[<RequireQualifiedAccess>]
module Foo8288 =
    let foo: Foo8288 = Foo8288.Foo Foo8287.foo

    let tryGetFoo (foo: Foo8288) : Foo8287 option =
        match foo with
        | Foo8288.Foo foo -> Some foo
        | Foo8288.Bar -> None
