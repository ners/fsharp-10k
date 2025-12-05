namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo579 =
    | Foo of Foo578
    | Bar

[<RequireQualifiedAccess>]
module Foo579 =
    let foo: Foo579 = Foo579.Foo Foo578.foo

    let tryGetFoo (foo: Foo579) : Foo578 option =
        match foo with
        | Foo579.Foo foo -> Some foo
        | Foo579.Bar -> None
