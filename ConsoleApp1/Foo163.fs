namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo163 =
    | Foo of Foo162
    | Bar

[<RequireQualifiedAccess>]
module Foo163 =
    let foo: Foo163 = Foo163.Foo Foo162.foo

    let tryGetFoo (foo: Foo163) : Foo162 option =
        match foo with
        | Foo163.Foo foo -> Some foo
        | Foo163.Bar -> None
