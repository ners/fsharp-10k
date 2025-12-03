namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7608 = Foo of Foo7607 | Bar

[<RequireQualifiedAccess>]
module Foo7608 =
    let foo: Foo7608 = Foo7608.Foo Foo7607.foo
