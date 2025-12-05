namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo70 =
    | Foo of Foo69
    | Bar

[<RequireQualifiedAccess>]
module Foo70 =
    let foo: Foo70 = Foo70.Foo Foo69.foo

    let tryGetFoo (foo: Foo70) : Foo69 option =
        match foo with
        | Foo70.Foo foo -> Some foo
        | Foo70.Bar -> None
