namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo226 =
    | Foo of Foo225
    | Bar

[<RequireQualifiedAccess>]
module Foo226 =
    let foo: Foo226 = Foo226.Foo Foo225.foo

    let tryGetFoo (foo: Foo226) : Foo225 option =
        match foo with
        | Foo226.Foo foo -> Some foo
        | Foo226.Bar -> None
