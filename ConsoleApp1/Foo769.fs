namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo769 = Foo of Foo768 | Bar

[<RequireQualifiedAccess>]
module Foo769 =
    let foo: Foo769 = Foo769.Foo Foo768.foo
