namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8326 =
    | Foo of Foo8325
    | Bar

[<RequireQualifiedAccess>]
module Foo8326 =
    let foo: Foo8326 = Foo8326.Foo Foo8325.foo

    let tryGetFoo (foo: Foo8326) : Foo8325 option =
        match foo with
        | Foo8326.Foo foo -> Some foo
        | Foo8326.Bar -> None
