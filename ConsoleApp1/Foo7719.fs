namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7719 = Foo of Foo7718 | Bar

[<RequireQualifiedAccess>]
module Foo7719 =
    let foo: Foo7719 = Foo7719.Foo Foo7718.foo
