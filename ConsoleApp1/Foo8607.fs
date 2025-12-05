namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8607 =
    | Foo of Foo8606
    | Bar

[<RequireQualifiedAccess>]
module Foo8607 =
    let foo: Foo8607 = Foo8607.Foo Foo8606.foo

    let tryGetFoo (foo: Foo8607) : Foo8606 option =
        match foo with
        | Foo8607.Foo foo -> Some foo
        | Foo8607.Bar -> None
