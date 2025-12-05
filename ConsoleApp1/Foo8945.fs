namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8945 =
    | Foo of Foo8944
    | Bar

[<RequireQualifiedAccess>]
module Foo8945 =
    let foo: Foo8945 = Foo8945.Foo Foo8944.foo

    let tryGetFoo (foo: Foo8945) : Foo8944 option =
        match foo with
        | Foo8945.Foo foo -> Some foo
        | Foo8945.Bar -> None
