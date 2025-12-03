namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo995 = Foo of Foo994 | Bar

[<RequireQualifiedAccess>]
module Foo995 =
    let foo: Foo995 = Foo995.Foo Foo994.foo
