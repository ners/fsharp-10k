namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8328 =
    | Foo of Foo8327
    | Bar

[<RequireQualifiedAccess>]
module Foo8328 =
    let foo: Foo8328 = Foo8328.Foo Foo8327.foo

    let tryGetFoo (foo: Foo8328) : Foo8327 option =
        match foo with
        | Foo8328.Foo foo -> Some foo
        | Foo8328.Bar -> None
