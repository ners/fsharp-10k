namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8938 =
    | Foo of Foo8937
    | Bar

[<RequireQualifiedAccess>]
module Foo8938 =
    let foo: Foo8938 = Foo8938.Foo Foo8937.foo

    let tryGetFoo (foo: Foo8938) : Foo8937 option =
        match foo with
        | Foo8938.Foo foo -> Some foo
        | Foo8938.Bar -> None
