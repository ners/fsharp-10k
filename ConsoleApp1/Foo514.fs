namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo514 = Foo of Foo513 | Bar

[<RequireQualifiedAccess>]
module Foo514 =
    let foo: Foo514 = Foo514.Foo Foo513.foo
