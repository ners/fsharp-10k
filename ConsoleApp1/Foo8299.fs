namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8299 =
    | Foo of Foo8298
    | Bar

[<RequireQualifiedAccess>]
module Foo8299 =
    let foo: Foo8299 = Foo8299.Foo Foo8298.foo

    let tryGetFoo (foo: Foo8299) : Foo8298 option =
        match foo with
        | Foo8299.Foo foo -> Some foo
        | Foo8299.Bar -> None
