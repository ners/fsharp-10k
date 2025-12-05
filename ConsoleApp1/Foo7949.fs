namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7949 =
    | Foo of Foo7948
    | Bar

[<RequireQualifiedAccess>]
module Foo7949 =
    let foo: Foo7949 = Foo7949.Foo Foo7948.foo

    let tryGetFoo (foo: Foo7949) : Foo7948 option =
        match foo with
        | Foo7949.Foo foo -> Some foo
        | Foo7949.Bar -> None
