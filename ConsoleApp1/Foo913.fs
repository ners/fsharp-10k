namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo913 =
    | Foo of Foo912
    | Bar

[<RequireQualifiedAccess>]
module Foo913 =
    let foo: Foo913 = Foo913.Foo Foo912.foo

    let tryGetFoo (foo: Foo913) : Foo912 option =
        match foo with
        | Foo913.Foo foo -> Some foo
        | Foo913.Bar -> None
