namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo222 =
    | Foo of Foo221
    | Bar

[<RequireQualifiedAccess>]
module Foo222 =
    let foo: Foo222 = Foo222.Foo Foo221.foo

    let tryGetFoo (foo: Foo222) : Foo221 option =
        match foo with
        | Foo222.Foo foo -> Some foo
        | Foo222.Bar -> None
