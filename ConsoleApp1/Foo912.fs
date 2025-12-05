namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo912 =
    | Foo of Foo911
    | Bar

[<RequireQualifiedAccess>]
module Foo912 =
    let foo: Foo912 = Foo912.Foo Foo911.foo

    let tryGetFoo (foo: Foo912) : Foo911 option =
        match foo with
        | Foo912.Foo foo -> Some foo
        | Foo912.Bar -> None
