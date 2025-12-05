namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8870 =
    | Foo of Foo8869
    | Bar

[<RequireQualifiedAccess>]
module Foo8870 =
    let foo: Foo8870 = Foo8870.Foo Foo8869.foo

    let tryGetFoo (foo: Foo8870) : Foo8869 option =
        match foo with
        | Foo8870.Foo foo -> Some foo
        | Foo8870.Bar -> None
