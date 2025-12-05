namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8479 =
    | Foo of Foo8478
    | Bar

[<RequireQualifiedAccess>]
module Foo8479 =
    let foo: Foo8479 = Foo8479.Foo Foo8478.foo

    let tryGetFoo (foo: Foo8479) : Foo8478 option =
        match foo with
        | Foo8479.Foo foo -> Some foo
        | Foo8479.Bar -> None
