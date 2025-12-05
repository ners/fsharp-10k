namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8098 =
    | Foo of Foo8097
    | Bar

[<RequireQualifiedAccess>]
module Foo8098 =
    let foo: Foo8098 = Foo8098.Foo Foo8097.foo

    let tryGetFoo (foo: Foo8098) : Foo8097 option =
        match foo with
        | Foo8098.Foo foo -> Some foo
        | Foo8098.Bar -> None
