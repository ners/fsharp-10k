namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7607 = Foo of Foo7606 | Bar

[<RequireQualifiedAccess>]
module Foo7607 =
    let foo: Foo7607 = Foo7607.Foo Foo7606.foo
