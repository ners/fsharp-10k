namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo190 = Foo of Foo189 | Bar

[<RequireQualifiedAccess>]
module Foo190 =
    let foo: Foo190 = Foo190.Foo Foo189.foo
