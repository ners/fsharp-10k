namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8152 =
    | Foo of Foo8151
    | Bar

[<RequireQualifiedAccess>]
module Foo8152 =
    let foo: Foo8152 = Foo8152.Foo Foo8151.foo

    let tryGetFoo (foo: Foo8152) : Foo8151 option =
        match foo with
        | Foo8152.Foo foo -> Some foo
        | Foo8152.Bar -> None
