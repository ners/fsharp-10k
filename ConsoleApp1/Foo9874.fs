namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9874 =
    | Foo of Foo9873
    | Bar

[<RequireQualifiedAccess>]
module Foo9874 =
    let foo: Foo9874 = Foo9874.Foo Foo9873.foo

    let tryGetFoo (foo: Foo9874) : Foo9873 option =
        match foo with
        | Foo9874.Foo foo -> Some foo
        | Foo9874.Bar -> None
